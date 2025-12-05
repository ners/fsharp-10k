namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8650 =
    | Foo of Foo8649
    | Bar

[<RequireQualifiedAccess>]
module Foo8650 =
    let foo: Foo8650 = Foo8650.Foo Foo8649.foo

    let tryGetFoo (foo: Foo8650) : Foo8649 option =
        match foo with
        | Foo8650.Foo foo -> Some foo
        | Foo8650.Bar -> None
