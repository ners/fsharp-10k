namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo175 =
    | Foo of Foo174
    | Bar

[<RequireQualifiedAccess>]
module Foo175 =
    let foo: Foo175 = Foo175.Foo Foo174.foo

    let tryGetFoo (foo: Foo175) : Foo174 option =
        match foo with
        | Foo175.Foo foo -> Some foo
        | Foo175.Bar -> None
