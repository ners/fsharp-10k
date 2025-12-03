namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8016 = Foo of Foo8015 | Bar

[<RequireQualifiedAccess>]
module Foo8016 =
    let foo: Foo8016 = Foo8016.Foo Foo8015.foo
