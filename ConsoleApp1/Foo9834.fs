namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9834 =
    | Foo of Foo9833
    | Bar

[<RequireQualifiedAccess>]
module Foo9834 =
    let foo: Foo9834 = Foo9834.Foo Foo9833.foo

    let tryGetFoo (foo: Foo9834) : Foo9833 option =
        match foo with
        | Foo9834.Foo foo -> Some foo
        | Foo9834.Bar -> None
