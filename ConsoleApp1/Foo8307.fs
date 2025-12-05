namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8307 =
    | Foo of Foo8306
    | Bar

[<RequireQualifiedAccess>]
module Foo8307 =
    let foo: Foo8307 = Foo8307.Foo Foo8306.foo

    let tryGetFoo (foo: Foo8307) : Foo8306 option =
        match foo with
        | Foo8307.Foo foo -> Some foo
        | Foo8307.Bar -> None
