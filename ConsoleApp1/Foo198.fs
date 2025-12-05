namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo198 =
    | Foo of Foo197
    | Bar

[<RequireQualifiedAccess>]
module Foo198 =
    let foo: Foo198 = Foo198.Foo Foo197.foo

    let tryGetFoo (foo: Foo198) : Foo197 option =
        match foo with
        | Foo198.Foo foo -> Some foo
        | Foo198.Bar -> None
