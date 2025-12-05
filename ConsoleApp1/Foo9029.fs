namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9029 =
    | Foo of Foo9028
    | Bar

[<RequireQualifiedAccess>]
module Foo9029 =
    let foo: Foo9029 = Foo9029.Foo Foo9028.foo

    let tryGetFoo (foo: Foo9029) : Foo9028 option =
        match foo with
        | Foo9029.Foo foo -> Some foo
        | Foo9029.Bar -> None
