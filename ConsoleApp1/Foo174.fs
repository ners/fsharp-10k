namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo174 = Foo of Foo173 | Bar

[<RequireQualifiedAccess>]
module Foo174 =
    let foo: Foo174 = Foo174.Foo Foo173.foo
