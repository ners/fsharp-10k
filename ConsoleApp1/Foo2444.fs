namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2444 =
    | Foo of Foo2443
    | Bar

[<RequireQualifiedAccess>]
module Foo2444 =
    let foo: Foo2444 = Foo2444.Foo Foo2443.foo

    let tryGetFoo (foo: Foo2444) : Foo2443 option =
        match foo with
        | Foo2444.Foo foo -> Some foo
        | Foo2444.Bar -> None
