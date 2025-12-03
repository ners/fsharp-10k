namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9072 = Foo of Foo9071 | Bar

[<RequireQualifiedAccess>]
module Foo9072 =
    let foo: Foo9072 = Foo9072.Foo Foo9071.foo
