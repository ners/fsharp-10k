namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8517 =
    | Foo of Foo8516
    | Bar

[<RequireQualifiedAccess>]
module Foo8517 =
    let foo: Foo8517 = Foo8517.Foo Foo8516.foo

    let tryGetFoo (foo: Foo8517) : Foo8516 option =
        match foo with
        | Foo8517.Foo foo -> Some foo
        | Foo8517.Bar -> None
