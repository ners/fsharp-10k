namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8875 =
    | Foo of Foo8874
    | Bar

[<RequireQualifiedAccess>]
module Foo8875 =
    let foo: Foo8875 = Foo8875.Foo Foo8874.foo

    let tryGetFoo (foo: Foo8875) : Foo8874 option =
        match foo with
        | Foo8875.Foo foo -> Some foo
        | Foo8875.Bar -> None
