namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8203 =
    | Foo of Foo8202
    | Bar

[<RequireQualifiedAccess>]
module Foo8203 =
    let foo: Foo8203 = Foo8203.Foo Foo8202.foo

    let tryGetFoo (foo: Foo8203) : Foo8202 option =
        match foo with
        | Foo8203.Foo foo -> Some foo
        | Foo8203.Bar -> None
