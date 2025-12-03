namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8270 = Foo of Foo8269 | Bar

[<RequireQualifiedAccess>]
module Foo8270 =
    let foo: Foo8270 = Foo8270.Foo Foo8269.foo
