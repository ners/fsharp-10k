namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5806 =
    | Foo of Foo5805
    | Bar

[<RequireQualifiedAccess>]
module Foo5806 =
    let foo: Foo5806 = Foo5806.Foo Foo5805.foo

    let tryGetFoo (foo: Foo5806) : Foo5805 option =
        match foo with
        | Foo5806.Foo foo -> Some foo
        | Foo5806.Bar -> None
