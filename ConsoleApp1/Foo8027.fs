namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8027 =
    | Foo of Foo8026
    | Bar

[<RequireQualifiedAccess>]
module Foo8027 =
    let foo: Foo8027 = Foo8027.Foo Foo8026.foo

    let tryGetFoo (foo: Foo8027) : Foo8026 option =
        match foo with
        | Foo8027.Foo foo -> Some foo
        | Foo8027.Bar -> None
