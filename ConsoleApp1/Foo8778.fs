namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8778 =
    | Foo of Foo8777
    | Bar

[<RequireQualifiedAccess>]
module Foo8778 =
    let foo: Foo8778 = Foo8778.Foo Foo8777.foo

    let tryGetFoo (foo: Foo8778) : Foo8777 option =
        match foo with
        | Foo8778.Foo foo -> Some foo
        | Foo8778.Bar -> None
