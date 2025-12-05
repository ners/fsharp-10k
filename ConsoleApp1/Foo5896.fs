namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5896 =
    | Foo of Foo5895
    | Bar

[<RequireQualifiedAccess>]
module Foo5896 =
    let foo: Foo5896 = Foo5896.Foo Foo5895.foo

    let tryGetFoo (foo: Foo5896) : Foo5895 option =
        match foo with
        | Foo5896.Foo foo -> Some foo
        | Foo5896.Bar -> None
