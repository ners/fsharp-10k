namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4736 =
    | Foo of Foo4735
    | Bar

[<RequireQualifiedAccess>]
module Foo4736 =
    let foo: Foo4736 = Foo4736.Foo Foo4735.foo

    let tryGetFoo (foo: Foo4736) : Foo4735 option =
        match foo with
        | Foo4736.Foo foo -> Some foo
        | Foo4736.Bar -> None
