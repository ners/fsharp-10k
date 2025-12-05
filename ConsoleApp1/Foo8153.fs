namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8153 =
    | Foo of Foo8152
    | Bar

[<RequireQualifiedAccess>]
module Foo8153 =
    let foo: Foo8153 = Foo8153.Foo Foo8152.foo

    let tryGetFoo (foo: Foo8153) : Foo8152 option =
        match foo with
        | Foo8153.Foo foo -> Some foo
        | Foo8153.Bar -> None
