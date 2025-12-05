namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5958 =
    | Foo of Foo5957
    | Bar

[<RequireQualifiedAccess>]
module Foo5958 =
    let foo: Foo5958 = Foo5958.Foo Foo5957.foo

    let tryGetFoo (foo: Foo5958) : Foo5957 option =
        match foo with
        | Foo5958.Foo foo -> Some foo
        | Foo5958.Bar -> None
