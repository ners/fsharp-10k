namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo707 =
    | Foo of Foo706
    | Bar

[<RequireQualifiedAccess>]
module Foo707 =
    let foo: Foo707 = Foo707.Foo Foo706.foo

    let tryGetFoo (foo: Foo707) : Foo706 option =
        match foo with
        | Foo707.Foo foo -> Some foo
        | Foo707.Bar -> None
