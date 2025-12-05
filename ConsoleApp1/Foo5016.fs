namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5016 =
    | Foo of Foo5015
    | Bar

[<RequireQualifiedAccess>]
module Foo5016 =
    let foo: Foo5016 = Foo5016.Foo Foo5015.foo

    let tryGetFoo (foo: Foo5016) : Foo5015 option =
        match foo with
        | Foo5016.Foo foo -> Some foo
        | Foo5016.Bar -> None
