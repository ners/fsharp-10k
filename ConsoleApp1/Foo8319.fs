namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8319 =
    | Foo of Foo8318
    | Bar

[<RequireQualifiedAccess>]
module Foo8319 =
    let foo: Foo8319 = Foo8319.Foo Foo8318.foo

    let tryGetFoo (foo: Foo8319) : Foo8318 option =
        match foo with
        | Foo8319.Foo foo -> Some foo
        | Foo8319.Bar -> None
