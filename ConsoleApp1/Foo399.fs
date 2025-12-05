namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo399 =
    | Foo of Foo398
    | Bar

[<RequireQualifiedAccess>]
module Foo399 =
    let foo: Foo399 = Foo399.Foo Foo398.foo

    let tryGetFoo (foo: Foo399) : Foo398 option =
        match foo with
        | Foo399.Foo foo -> Some foo
        | Foo399.Bar -> None
