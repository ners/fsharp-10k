namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo809 = Foo of Foo808 | Bar

[<RequireQualifiedAccess>]
module Foo809 =
    let foo: Foo809 = Foo809.Foo Foo808.foo
