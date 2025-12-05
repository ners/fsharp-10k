namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2431 =
    | Foo of Foo2430
    | Bar

[<RequireQualifiedAccess>]
module Foo2431 =
    let foo: Foo2431 = Foo2431.Foo Foo2430.foo

    let tryGetFoo (foo: Foo2431) : Foo2430 option =
        match foo with
        | Foo2431.Foo foo -> Some foo
        | Foo2431.Bar -> None
