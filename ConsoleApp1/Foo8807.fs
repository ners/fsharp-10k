namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8807 =
    | Foo of Foo8806
    | Bar

[<RequireQualifiedAccess>]
module Foo8807 =
    let foo: Foo8807 = Foo8807.Foo Foo8806.foo

    let tryGetFoo (foo: Foo8807) : Foo8806 option =
        match foo with
        | Foo8807.Foo foo -> Some foo
        | Foo8807.Bar -> None
