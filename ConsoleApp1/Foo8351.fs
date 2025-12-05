namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8351 =
    | Foo of Foo8350
    | Bar

[<RequireQualifiedAccess>]
module Foo8351 =
    let foo: Foo8351 = Foo8351.Foo Foo8350.foo

    let tryGetFoo (foo: Foo8351) : Foo8350 option =
        match foo with
        | Foo8351.Foo foo -> Some foo
        | Foo8351.Bar -> None
