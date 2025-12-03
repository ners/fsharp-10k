namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8197 = Foo of Foo8196 | Bar

[<RequireQualifiedAccess>]
module Foo8197 =
    let foo: Foo8197 = Foo8197.Foo Foo8196.foo
