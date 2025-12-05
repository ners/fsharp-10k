namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4665 =
    | Foo of Foo4664
    | Bar

[<RequireQualifiedAccess>]
module Foo4665 =
    let foo: Foo4665 = Foo4665.Foo Foo4664.foo

    let tryGetFoo (foo: Foo4665) : Foo4664 option =
        match foo with
        | Foo4665.Foo foo -> Some foo
        | Foo4665.Bar -> None
