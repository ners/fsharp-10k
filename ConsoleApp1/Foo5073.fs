namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5073 =
    | Foo of Foo5072
    | Bar

[<RequireQualifiedAccess>]
module Foo5073 =
    let foo: Foo5073 = Foo5073.Foo Foo5072.foo

    let tryGetFoo (foo: Foo5073) : Foo5072 option =
        match foo with
        | Foo5073.Foo foo -> Some foo
        | Foo5073.Bar -> None
