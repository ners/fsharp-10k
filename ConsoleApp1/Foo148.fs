namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo148 =
    | Foo of Foo147
    | Bar

[<RequireQualifiedAccess>]
module Foo148 =
    let foo: Foo148 = Foo148.Foo Foo147.foo

    let tryGetFoo (foo: Foo148) : Foo147 option =
        match foo with
        | Foo148.Foo foo -> Some foo
        | Foo148.Bar -> None
