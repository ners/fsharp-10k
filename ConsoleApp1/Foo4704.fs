namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4704 =
    | Foo of Foo4703
    | Bar

[<RequireQualifiedAccess>]
module Foo4704 =
    let foo: Foo4704 = Foo4704.Foo Foo4703.foo

    let tryGetFoo (foo: Foo4704) : Foo4703 option =
        match foo with
        | Foo4704.Foo foo -> Some foo
        | Foo4704.Bar -> None
