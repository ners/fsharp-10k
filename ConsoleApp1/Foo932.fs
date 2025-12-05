namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo932 =
    | Foo of Foo931
    | Bar

[<RequireQualifiedAccess>]
module Foo932 =
    let foo: Foo932 = Foo932.Foo Foo931.foo

    let tryGetFoo (foo: Foo932) : Foo931 option =
        match foo with
        | Foo932.Foo foo -> Some foo
        | Foo932.Bar -> None
