namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5152 =
    | Foo of Foo5151
    | Bar

[<RequireQualifiedAccess>]
module Foo5152 =
    let foo: Foo5152 = Foo5152.Foo Foo5151.foo

    let tryGetFoo (foo: Foo5152) : Foo5151 option =
        match foo with
        | Foo5152.Foo foo -> Some foo
        | Foo5152.Bar -> None
