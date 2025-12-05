namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5961 =
    | Foo of Foo5960
    | Bar

[<RequireQualifiedAccess>]
module Foo5961 =
    let foo: Foo5961 = Foo5961.Foo Foo5960.foo

    let tryGetFoo (foo: Foo5961) : Foo5960 option =
        match foo with
        | Foo5961.Foo foo -> Some foo
        | Foo5961.Bar -> None
