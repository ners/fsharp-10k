namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8618 =
    | Foo of Foo8617
    | Bar

[<RequireQualifiedAccess>]
module Foo8618 =
    let foo: Foo8618 = Foo8618.Foo Foo8617.foo

    let tryGetFoo (foo: Foo8618) : Foo8617 option =
        match foo with
        | Foo8618.Foo foo -> Some foo
        | Foo8618.Bar -> None
