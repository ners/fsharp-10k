namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8452 =
    | Foo of Foo8451
    | Bar

[<RequireQualifiedAccess>]
module Foo8452 =
    let foo: Foo8452 = Foo8452.Foo Foo8451.foo

    let tryGetFoo (foo: Foo8452) : Foo8451 option =
        match foo with
        | Foo8452.Foo foo -> Some foo
        | Foo8452.Bar -> None
