namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8847 = Foo of Foo8846 | Bar

[<RequireQualifiedAccess>]
module Foo8847 =
    let foo: Foo8847 = Foo8847.Foo Foo8846.foo
