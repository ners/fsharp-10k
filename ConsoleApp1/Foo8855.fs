namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8855 = Foo of Foo8854 | Bar

[<RequireQualifiedAccess>]
module Foo8855 =
    let foo: Foo8855 = Foo8855.Foo Foo8854.foo
