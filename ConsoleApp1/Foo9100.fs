namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9100 =
    | Foo of Foo9099
    | Bar

[<RequireQualifiedAccess>]
module Foo9100 =
    let foo: Foo9100 = Foo9100.Foo Foo9099.foo

    let tryGetFoo (foo: Foo9100) : Foo9099 option =
        match foo with
        | Foo9100.Foo foo -> Some foo
        | Foo9100.Bar -> None
