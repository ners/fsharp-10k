namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5074 =
    | Foo of Foo5073
    | Bar

[<RequireQualifiedAccess>]
module Foo5074 =
    let foo: Foo5074 = Foo5074.Foo Foo5073.foo

    let tryGetFoo (foo: Foo5074) : Foo5073 option =
        match foo with
        | Foo5074.Foo foo -> Some foo
        | Foo5074.Bar -> None
