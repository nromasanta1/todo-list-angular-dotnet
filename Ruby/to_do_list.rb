#CORE-FEATURES
  #Show a list of TODO items to the user.
  #Allow the user to add a new TODO item.
  #Allow the user to delete a TODO item.

#FRONT-END
  #Build with latest Angular.
  #Create UI to display the TODO list.
  #Add input field + button to add a TODO.
  #Add delete button for each TODO.

#BACK-END
  #Build with latest .NET Web API.
  #Store TODO items in memory (e.g., list/array, no database).
  #Create API endpoints for:
    #GET: Return all TODO items.
    #POST: Add a new TODO item.
    #DELETE: Remove a TODO item by ID.

to_do_list = []
puts 'List your to do items'
loop do
  to_do_item = gets.chomp
  break if to_do_item.empty?

  to_do_list << to_do_item
end

def print_list(to_do_list)
  to_do_list.each_with_index do |to_do_item, index|
    puts "#{index + 1} - #{to_do_item}"
  end
end

def delete_item(to_do_list)
  loop do
    puts 'Select an item to delete otherwise type 0: '
    index = gets.chomp.to_i

    break if index.zero?

    to_do_list.delete_at(index - 1)

    print_list(to_do_list)
  end
end

puts 'Your to do list...'
print_list(to_do_list)
delete_item(to_do_list)
print_list(to_do_list)
