namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4427 =
    | Foo of Foo4426
    | Bar

[<RequireQualifiedAccess>]
module Foo4427 =
    let foo: Foo4427 = Foo4427.Foo Foo4426.foo

    let tryGetFoo (foo: Foo4427) : Foo4426 option =
        match foo with
        | Foo4427.Foo foo -> Some foo
        | Foo4427.Bar -> None
