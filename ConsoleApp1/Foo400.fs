namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo400 =
    | Foo of Foo399
    | Bar

[<RequireQualifiedAccess>]
module Foo400 =
    let foo: Foo400 = Foo400.Foo Foo399.foo

    let tryGetFoo (foo: Foo400) : Foo399 option =
        match foo with
        | Foo400.Foo foo -> Some foo
        | Foo400.Bar -> None
