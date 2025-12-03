namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3064 = Foo of Foo3063 | Bar

[<RequireQualifiedAccess>]
module Foo3064 =
    let foo: Foo3064 = Foo3064.Foo Foo3063.foo
