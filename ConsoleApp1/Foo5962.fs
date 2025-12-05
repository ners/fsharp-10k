namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5962 =
    | Foo of Foo5961
    | Bar

[<RequireQualifiedAccess>]
module Foo5962 =
    let foo: Foo5962 = Foo5962.Foo Foo5961.foo

    let tryGetFoo (foo: Foo5962) : Foo5961 option =
        match foo with
        | Foo5962.Foo foo -> Some foo
        | Foo5962.Bar -> None
