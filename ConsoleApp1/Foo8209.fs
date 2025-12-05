namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8209 =
    | Foo of Foo8208
    | Bar

[<RequireQualifiedAccess>]
module Foo8209 =
    let foo: Foo8209 = Foo8209.Foo Foo8208.foo

    let tryGetFoo (foo: Foo8209) : Foo8208 option =
        match foo with
        | Foo8209.Foo foo -> Some foo
        | Foo8209.Bar -> None
