namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3234 =
    | Foo of Foo3233
    | Bar

[<RequireQualifiedAccess>]
module Foo3234 =
    let foo: Foo3234 = Foo3234.Foo Foo3233.foo

    let tryGetFoo (foo: Foo3234) : Foo3233 option =
        match foo with
        | Foo3234.Foo foo -> Some foo
        | Foo3234.Bar -> None
