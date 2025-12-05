namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9751 =
    | Foo of Foo9750
    | Bar

[<RequireQualifiedAccess>]
module Foo9751 =
    let foo: Foo9751 = Foo9751.Foo Foo9750.foo

    let tryGetFoo (foo: Foo9751) : Foo9750 option =
        match foo with
        | Foo9751.Foo foo -> Some foo
        | Foo9751.Bar -> None
