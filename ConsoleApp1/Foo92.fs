namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo92 =
    | Foo of Foo91
    | Bar

[<RequireQualifiedAccess>]
module Foo92 =
    let foo: Foo92 = Foo92.Foo Foo91.foo

    let tryGetFoo (foo: Foo92) : Foo91 option =
        match foo with
        | Foo92.Foo foo -> Some foo
        | Foo92.Bar -> None
