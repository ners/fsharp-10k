namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4932 =
    | Foo of Foo4931
    | Bar

[<RequireQualifiedAccess>]
module Foo4932 =
    let foo: Foo4932 = Foo4932.Foo Foo4931.foo

    let tryGetFoo (foo: Foo4932) : Foo4931 option =
        match foo with
        | Foo4932.Foo foo -> Some foo
        | Foo4932.Bar -> None
