namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5941 =
    | Foo of Foo5940
    | Bar

[<RequireQualifiedAccess>]
module Foo5941 =
    let foo: Foo5941 = Foo5941.Foo Foo5940.foo

    let tryGetFoo (foo: Foo5941) : Foo5940 option =
        match foo with
        | Foo5941.Foo foo -> Some foo
        | Foo5941.Bar -> None
