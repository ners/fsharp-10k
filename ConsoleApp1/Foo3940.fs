namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3940 =
    | Foo of Foo3939
    | Bar

[<RequireQualifiedAccess>]
module Foo3940 =
    let foo: Foo3940 = Foo3940.Foo Foo3939.foo

    let tryGetFoo (foo: Foo3940) : Foo3939 option =
        match foo with
        | Foo3940.Foo foo -> Some foo
        | Foo3940.Bar -> None
