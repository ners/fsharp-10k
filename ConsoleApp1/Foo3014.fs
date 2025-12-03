namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3014 = Foo of Foo3013 | Bar

[<RequireQualifiedAccess>]
module Foo3014 =
    let foo: Foo3014 = Foo3014.Foo Foo3013.foo
