namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8365 = Foo of Foo8364 | Bar

[<RequireQualifiedAccess>]
module Foo8365 =
    let foo: Foo8365 = Foo8365.Foo Foo8364.foo
