namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3922 =
    | Foo of Foo3921
    | Bar

[<RequireQualifiedAccess>]
module Foo3922 =
    let foo: Foo3922 = Foo3922.Foo Foo3921.foo

    let tryGetFoo (foo: Foo3922) : Foo3921 option =
        match foo with
        | Foo3922.Foo foo -> Some foo
        | Foo3922.Bar -> None
