namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4148 =
    | Foo of Foo4147
    | Bar

[<RequireQualifiedAccess>]
module Foo4148 =
    let foo: Foo4148 = Foo4148.Foo Foo4147.foo

    let tryGetFoo (foo: Foo4148) : Foo4147 option =
        match foo with
        | Foo4148.Foo foo -> Some foo
        | Foo4148.Bar -> None
