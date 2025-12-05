namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9166 =
    | Foo of Foo9165
    | Bar

[<RequireQualifiedAccess>]
module Foo9166 =
    let foo: Foo9166 = Foo9166.Foo Foo9165.foo

    let tryGetFoo (foo: Foo9166) : Foo9165 option =
        match foo with
        | Foo9166.Foo foo -> Some foo
        | Foo9166.Bar -> None
