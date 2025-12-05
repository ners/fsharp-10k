namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2326 =
    | Foo of Foo2325
    | Bar

[<RequireQualifiedAccess>]
module Foo2326 =
    let foo: Foo2326 = Foo2326.Foo Foo2325.foo

    let tryGetFoo (foo: Foo2326) : Foo2325 option =
        match foo with
        | Foo2326.Foo foo -> Some foo
        | Foo2326.Bar -> None
